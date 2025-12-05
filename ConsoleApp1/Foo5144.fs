namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5144 =
    | Foo of Foo5143
    | Bar

[<RequireQualifiedAccess>]
module Foo5144 =
    let foo: Foo5144 = Foo5144.Foo Foo5143.foo

    let tryGetFoo (foo: Foo5144) : Foo5143 option =
        match foo with
        | Foo5144.Foo foo -> Some foo
        | Foo5144.Bar -> None
