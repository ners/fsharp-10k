namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo41 =
    | Foo of Foo40
    | Bar

[<RequireQualifiedAccess>]
module Foo41 =
    let foo: Foo41 = Foo41.Foo Foo40.foo

    let tryGetFoo (foo: Foo41) : Foo40 option =
        match foo with
        | Foo41.Foo foo -> Some foo
        | Foo41.Bar -> None
