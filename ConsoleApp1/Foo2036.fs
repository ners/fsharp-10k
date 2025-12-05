namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2036 =
    | Foo of Foo2035
    | Bar

[<RequireQualifiedAccess>]
module Foo2036 =
    let foo: Foo2036 = Foo2036.Foo Foo2035.foo

    let tryGetFoo (foo: Foo2036) : Foo2035 option =
        match foo with
        | Foo2036.Foo foo -> Some foo
        | Foo2036.Bar -> None
