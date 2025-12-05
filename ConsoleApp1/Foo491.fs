namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo491 =
    | Foo of Foo490
    | Bar

[<RequireQualifiedAccess>]
module Foo491 =
    let foo: Foo491 = Foo491.Foo Foo490.foo

    let tryGetFoo (foo: Foo491) : Foo490 option =
        match foo with
        | Foo491.Foo foo -> Some foo
        | Foo491.Bar -> None
