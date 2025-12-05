namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8953 =
    | Foo of Foo8952
    | Bar

[<RequireQualifiedAccess>]
module Foo8953 =
    let foo: Foo8953 = Foo8953.Foo Foo8952.foo

    let tryGetFoo (foo: Foo8953) : Foo8952 option =
        match foo with
        | Foo8953.Foo foo -> Some foo
        | Foo8953.Bar -> None
