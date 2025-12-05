namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8954 =
    | Foo of Foo8953
    | Bar

[<RequireQualifiedAccess>]
module Foo8954 =
    let foo: Foo8954 = Foo8954.Foo Foo8953.foo

    let tryGetFoo (foo: Foo8954) : Foo8953 option =
        match foo with
        | Foo8954.Foo foo -> Some foo
        | Foo8954.Bar -> None
