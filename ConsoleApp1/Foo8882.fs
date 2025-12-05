namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8882 =
    | Foo of Foo8881
    | Bar

[<RequireQualifiedAccess>]
module Foo8882 =
    let foo: Foo8882 = Foo8882.Foo Foo8881.foo

    let tryGetFoo (foo: Foo8882) : Foo8881 option =
        match foo with
        | Foo8882.Foo foo -> Some foo
        | Foo8882.Bar -> None
