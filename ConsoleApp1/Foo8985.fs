namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8985 =
    | Foo of Foo8984
    | Bar

[<RequireQualifiedAccess>]
module Foo8985 =
    let foo: Foo8985 = Foo8985.Foo Foo8984.foo

    let tryGetFoo (foo: Foo8985) : Foo8984 option =
        match foo with
        | Foo8985.Foo foo -> Some foo
        | Foo8985.Bar -> None
