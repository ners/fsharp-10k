namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo751 =
    | Foo of Foo750
    | Bar

[<RequireQualifiedAccess>]
module Foo751 =
    let foo: Foo751 = Foo751.Foo Foo750.foo

    let tryGetFoo (foo: Foo751) : Foo750 option =
        match foo with
        | Foo751.Foo foo -> Some foo
        | Foo751.Bar -> None
