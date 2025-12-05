namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo11 =
    | Foo of Foo10
    | Bar

[<RequireQualifiedAccess>]
module Foo11 =
    let foo: Foo11 = Foo11.Foo Foo10.foo

    let tryGetFoo (foo: Foo11) : Foo10 option =
        match foo with
        | Foo11.Foo foo -> Some foo
        | Foo11.Bar -> None
