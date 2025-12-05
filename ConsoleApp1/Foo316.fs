namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo316 =
    | Foo of Foo315
    | Bar

[<RequireQualifiedAccess>]
module Foo316 =
    let foo: Foo316 = Foo316.Foo Foo315.foo

    let tryGetFoo (foo: Foo316) : Foo315 option =
        match foo with
        | Foo316.Foo foo -> Some foo
        | Foo316.Bar -> None
