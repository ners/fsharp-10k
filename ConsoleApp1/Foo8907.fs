namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8907 =
    | Foo of Foo8906
    | Bar

[<RequireQualifiedAccess>]
module Foo8907 =
    let foo: Foo8907 = Foo8907.Foo Foo8906.foo

    let tryGetFoo (foo: Foo8907) : Foo8906 option =
        match foo with
        | Foo8907.Foo foo -> Some foo
        | Foo8907.Bar -> None
