namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8849 =
    | Foo of Foo8848
    | Bar

[<RequireQualifiedAccess>]
module Foo8849 =
    let foo: Foo8849 = Foo8849.Foo Foo8848.foo

    let tryGetFoo (foo: Foo8849) : Foo8848 option =
        match foo with
        | Foo8849.Foo foo -> Some foo
        | Foo8849.Bar -> None
