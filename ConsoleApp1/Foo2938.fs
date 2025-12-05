namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2938 =
    | Foo of Foo2937
    | Bar

[<RequireQualifiedAccess>]
module Foo2938 =
    let foo: Foo2938 = Foo2938.Foo Foo2937.foo

    let tryGetFoo (foo: Foo2938) : Foo2937 option =
        match foo with
        | Foo2938.Foo foo -> Some foo
        | Foo2938.Bar -> None
