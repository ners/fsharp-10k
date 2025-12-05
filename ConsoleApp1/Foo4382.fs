namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4382 =
    | Foo of Foo4381
    | Bar

[<RequireQualifiedAccess>]
module Foo4382 =
    let foo: Foo4382 = Foo4382.Foo Foo4381.foo

    let tryGetFoo (foo: Foo4382) : Foo4381 option =
        match foo with
        | Foo4382.Foo foo -> Some foo
        | Foo4382.Bar -> None
