namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9380 =
    | Foo of Foo9379
    | Bar

[<RequireQualifiedAccess>]
module Foo9380 =
    let foo: Foo9380 = Foo9380.Foo Foo9379.foo

    let tryGetFoo (foo: Foo9380) : Foo9379 option =
        match foo with
        | Foo9380.Foo foo -> Some foo
        | Foo9380.Bar -> None
