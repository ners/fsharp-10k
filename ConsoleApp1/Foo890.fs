namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo890 =
    | Foo of Foo889
    | Bar

[<RequireQualifiedAccess>]
module Foo890 =
    let foo: Foo890 = Foo890.Foo Foo889.foo

    let tryGetFoo (foo: Foo890) : Foo889 option =
        match foo with
        | Foo890.Foo foo -> Some foo
        | Foo890.Bar -> None
