namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2962 =
    | Foo of Foo2961
    | Bar

[<RequireQualifiedAccess>]
module Foo2962 =
    let foo: Foo2962 = Foo2962.Foo Foo2961.foo

    let tryGetFoo (foo: Foo2962) : Foo2961 option =
        match foo with
        | Foo2962.Foo foo -> Some foo
        | Foo2962.Bar -> None
