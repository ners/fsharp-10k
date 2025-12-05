namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo29 =
    | Foo of Foo28
    | Bar

[<RequireQualifiedAccess>]
module Foo29 =
    let foo: Foo29 = Foo29.Foo Foo28.foo

    let tryGetFoo (foo: Foo29) : Foo28 option =
        match foo with
        | Foo29.Foo foo -> Some foo
        | Foo29.Bar -> None
