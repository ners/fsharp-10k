namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8060 =
    | Foo of Foo8059
    | Bar

[<RequireQualifiedAccess>]
module Foo8060 =
    let foo: Foo8060 = Foo8060.Foo Foo8059.foo

    let tryGetFoo (foo: Foo8060) : Foo8059 option =
        match foo with
        | Foo8060.Foo foo -> Some foo
        | Foo8060.Bar -> None
