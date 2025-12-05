namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2891 =
    | Foo of Foo2890
    | Bar

[<RequireQualifiedAccess>]
module Foo2891 =
    let foo: Foo2891 = Foo2891.Foo Foo2890.foo

    let tryGetFoo (foo: Foo2891) : Foo2890 option =
        match foo with
        | Foo2891.Foo foo -> Some foo
        | Foo2891.Bar -> None
