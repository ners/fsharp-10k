namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo232 =
    | Foo of Foo231
    | Bar

[<RequireQualifiedAccess>]
module Foo232 =
    let foo: Foo232 = Foo232.Foo Foo231.foo

    let tryGetFoo (foo: Foo232) : Foo231 option =
        match foo with
        | Foo232.Foo foo -> Some foo
        | Foo232.Bar -> None
