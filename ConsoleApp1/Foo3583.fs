namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3583 =
    | Foo of Foo3582
    | Bar

[<RequireQualifiedAccess>]
module Foo3583 =
    let foo: Foo3583 = Foo3583.Foo Foo3582.foo

    let tryGetFoo (foo: Foo3583) : Foo3582 option =
        match foo with
        | Foo3583.Foo foo -> Some foo
        | Foo3583.Bar -> None
