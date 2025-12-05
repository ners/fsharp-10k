namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1890 =
    | Foo of Foo1889
    | Bar

[<RequireQualifiedAccess>]
module Foo1890 =
    let foo: Foo1890 = Foo1890.Foo Foo1889.foo

    let tryGetFoo (foo: Foo1890) : Foo1889 option =
        match foo with
        | Foo1890.Foo foo -> Some foo
        | Foo1890.Bar -> None
