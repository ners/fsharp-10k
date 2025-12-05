namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8976 =
    | Foo of Foo8975
    | Bar

[<RequireQualifiedAccess>]
module Foo8976 =
    let foo: Foo8976 = Foo8976.Foo Foo8975.foo

    let tryGetFoo (foo: Foo8976) : Foo8975 option =
        match foo with
        | Foo8976.Foo foo -> Some foo
        | Foo8976.Bar -> None
