namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8969 =
    | Foo of Foo8968
    | Bar

[<RequireQualifiedAccess>]
module Foo8969 =
    let foo: Foo8969 = Foo8969.Foo Foo8968.foo

    let tryGetFoo (foo: Foo8969) : Foo8968 option =
        match foo with
        | Foo8969.Foo foo -> Some foo
        | Foo8969.Bar -> None
