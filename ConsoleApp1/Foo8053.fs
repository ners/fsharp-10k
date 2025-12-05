namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8053 =
    | Foo of Foo8052
    | Bar

[<RequireQualifiedAccess>]
module Foo8053 =
    let foo: Foo8053 = Foo8053.Foo Foo8052.foo

    let tryGetFoo (foo: Foo8053) : Foo8052 option =
        match foo with
        | Foo8053.Foo foo -> Some foo
        | Foo8053.Bar -> None
