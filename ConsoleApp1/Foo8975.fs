namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8975 =
    | Foo of Foo8974
    | Bar

[<RequireQualifiedAccess>]
module Foo8975 =
    let foo: Foo8975 = Foo8975.Foo Foo8974.foo

    let tryGetFoo (foo: Foo8975) : Foo8974 option =
        match foo with
        | Foo8975.Foo foo -> Some foo
        | Foo8975.Bar -> None
