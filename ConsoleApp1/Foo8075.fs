namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8075 =
    | Foo of Foo8074
    | Bar

[<RequireQualifiedAccess>]
module Foo8075 =
    let foo: Foo8075 = Foo8075.Foo Foo8074.foo

    let tryGetFoo (foo: Foo8075) : Foo8074 option =
        match foo with
        | Foo8075.Foo foo -> Some foo
        | Foo8075.Bar -> None
