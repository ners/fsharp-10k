namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo576 =
    | Foo of Foo575
    | Bar

[<RequireQualifiedAccess>]
module Foo576 =
    let foo: Foo576 = Foo576.Foo Foo575.foo

    let tryGetFoo (foo: Foo576) : Foo575 option =
        match foo with
        | Foo576.Foo foo -> Some foo
        | Foo576.Bar -> None
