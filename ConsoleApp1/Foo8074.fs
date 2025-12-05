namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8074 =
    | Foo of Foo8073
    | Bar

[<RequireQualifiedAccess>]
module Foo8074 =
    let foo: Foo8074 = Foo8074.Foo Foo8073.foo

    let tryGetFoo (foo: Foo8074) : Foo8073 option =
        match foo with
        | Foo8074.Foo foo -> Some foo
        | Foo8074.Bar -> None
