namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8602 =
    | Foo of Foo8601
    | Bar

[<RequireQualifiedAccess>]
module Foo8602 =
    let foo: Foo8602 = Foo8602.Foo Foo8601.foo

    let tryGetFoo (foo: Foo8602) : Foo8601 option =
        match foo with
        | Foo8602.Foo foo -> Some foo
        | Foo8602.Bar -> None
