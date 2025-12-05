namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8888 =
    | Foo of Foo8887
    | Bar

[<RequireQualifiedAccess>]
module Foo8888 =
    let foo: Foo8888 = Foo8888.Foo Foo8887.foo

    let tryGetFoo (foo: Foo8888) : Foo8887 option =
        match foo with
        | Foo8888.Foo foo -> Some foo
        | Foo8888.Bar -> None
