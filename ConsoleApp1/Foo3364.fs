namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3364 =
    | Foo of Foo3363
    | Bar

[<RequireQualifiedAccess>]
module Foo3364 =
    let foo: Foo3364 = Foo3364.Foo Foo3363.foo

    let tryGetFoo (foo: Foo3364) : Foo3363 option =
        match foo with
        | Foo3364.Foo foo -> Some foo
        | Foo3364.Bar -> None
