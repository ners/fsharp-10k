namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3489 =
    | Foo of Foo3488
    | Bar

[<RequireQualifiedAccess>]
module Foo3489 =
    let foo: Foo3489 = Foo3489.Foo Foo3488.foo

    let tryGetFoo (foo: Foo3489) : Foo3488 option =
        match foo with
        | Foo3489.Foo foo -> Some foo
        | Foo3489.Bar -> None
