namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8964 =
    | Foo of Foo8963
    | Bar

[<RequireQualifiedAccess>]
module Foo8964 =
    let foo: Foo8964 = Foo8964.Foo Foo8963.foo

    let tryGetFoo (foo: Foo8964) : Foo8963 option =
        match foo with
        | Foo8964.Foo foo -> Some foo
        | Foo8964.Bar -> None
