namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8380 =
    | Foo of Foo8379
    | Bar

[<RequireQualifiedAccess>]
module Foo8380 =
    let foo: Foo8380 = Foo8380.Foo Foo8379.foo

    let tryGetFoo (foo: Foo8380) : Foo8379 option =
        match foo with
        | Foo8380.Foo foo -> Some foo
        | Foo8380.Bar -> None
