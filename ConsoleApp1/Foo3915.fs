namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3915 =
    | Foo of Foo3914
    | Bar

[<RequireQualifiedAccess>]
module Foo3915 =
    let foo: Foo3915 = Foo3915.Foo Foo3914.foo

    let tryGetFoo (foo: Foo3915) : Foo3914 option =
        match foo with
        | Foo3915.Foo foo -> Some foo
        | Foo3915.Bar -> None
