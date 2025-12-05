namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2914 =
    | Foo of Foo2913
    | Bar

[<RequireQualifiedAccess>]
module Foo2914 =
    let foo: Foo2914 = Foo2914.Foo Foo2913.foo

    let tryGetFoo (foo: Foo2914) : Foo2913 option =
        match foo with
        | Foo2914.Foo foo -> Some foo
        | Foo2914.Bar -> None
