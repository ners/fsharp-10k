namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1891 =
    | Foo of Foo1890
    | Bar

[<RequireQualifiedAccess>]
module Foo1891 =
    let foo: Foo1891 = Foo1891.Foo Foo1890.foo

    let tryGetFoo (foo: Foo1891) : Foo1890 option =
        match foo with
        | Foo1891.Foo foo -> Some foo
        | Foo1891.Bar -> None
