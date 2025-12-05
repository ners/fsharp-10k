namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8702 =
    | Foo of Foo8701
    | Bar

[<RequireQualifiedAccess>]
module Foo8702 =
    let foo: Foo8702 = Foo8702.Foo Foo8701.foo

    let tryGetFoo (foo: Foo8702) : Foo8701 option =
        match foo with
        | Foo8702.Foo foo -> Some foo
        | Foo8702.Bar -> None
