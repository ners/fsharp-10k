namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo310 =
    | Foo of Foo309
    | Bar

[<RequireQualifiedAccess>]
module Foo310 =
    let foo: Foo310 = Foo310.Foo Foo309.foo

    let tryGetFoo (foo: Foo310) : Foo309 option =
        match foo with
        | Foo310.Foo foo -> Some foo
        | Foo310.Bar -> None
