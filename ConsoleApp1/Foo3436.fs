namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3436 =
    | Foo of Foo3435
    | Bar

[<RequireQualifiedAccess>]
module Foo3436 =
    let foo: Foo3436 = Foo3436.Foo Foo3435.foo

    let tryGetFoo (foo: Foo3436) : Foo3435 option =
        match foo with
        | Foo3436.Foo foo -> Some foo
        | Foo3436.Bar -> None
