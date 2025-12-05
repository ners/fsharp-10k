namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo263 =
    | Foo of Foo262
    | Bar

[<RequireQualifiedAccess>]
module Foo263 =
    let foo: Foo263 = Foo263.Foo Foo262.foo

    let tryGetFoo (foo: Foo263) : Foo262 option =
        match foo with
        | Foo263.Foo foo -> Some foo
        | Foo263.Bar -> None
