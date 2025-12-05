namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2937 =
    | Foo of Foo2936
    | Bar

[<RequireQualifiedAccess>]
module Foo2937 =
    let foo: Foo2937 = Foo2937.Foo Foo2936.foo

    let tryGetFoo (foo: Foo2937) : Foo2936 option =
        match foo with
        | Foo2937.Foo foo -> Some foo
        | Foo2937.Bar -> None
