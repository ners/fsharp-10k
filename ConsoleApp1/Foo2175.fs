namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2175 =
    | Foo of Foo2174
    | Bar

[<RequireQualifiedAccess>]
module Foo2175 =
    let foo: Foo2175 = Foo2175.Foo Foo2174.foo

    let tryGetFoo (foo: Foo2175) : Foo2174 option =
        match foo with
        | Foo2175.Foo foo -> Some foo
        | Foo2175.Bar -> None
