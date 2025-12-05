namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4703 =
    | Foo of Foo4702
    | Bar

[<RequireQualifiedAccess>]
module Foo4703 =
    let foo: Foo4703 = Foo4703.Foo Foo4702.foo

    let tryGetFoo (foo: Foo4703) : Foo4702 option =
        match foo with
        | Foo4703.Foo foo -> Some foo
        | Foo4703.Bar -> None
