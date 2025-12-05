namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo577 =
    | Foo of Foo576
    | Bar

[<RequireQualifiedAccess>]
module Foo577 =
    let foo: Foo577 = Foo577.Foo Foo576.foo

    let tryGetFoo (foo: Foo577) : Foo576 option =
        match foo with
        | Foo577.Foo foo -> Some foo
        | Foo577.Bar -> None
