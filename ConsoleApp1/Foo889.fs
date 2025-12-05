namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo889 =
    | Foo of Foo888
    | Bar

[<RequireQualifiedAccess>]
module Foo889 =
    let foo: Foo889 = Foo889.Foo Foo888.foo

    let tryGetFoo (foo: Foo889) : Foo888 option =
        match foo with
        | Foo889.Foo foo -> Some foo
        | Foo889.Bar -> None
