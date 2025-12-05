namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo583 =
    | Foo of Foo582
    | Bar

[<RequireQualifiedAccess>]
module Foo583 =
    let foo: Foo583 = Foo583.Foo Foo582.foo

    let tryGetFoo (foo: Foo583) : Foo582 option =
        match foo with
        | Foo583.Foo foo -> Some foo
        | Foo583.Bar -> None
