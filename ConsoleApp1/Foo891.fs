namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo891 =
    | Foo of Foo890
    | Bar

[<RequireQualifiedAccess>]
module Foo891 =
    let foo: Foo891 = Foo891.Foo Foo890.foo

    let tryGetFoo (foo: Foo891) : Foo890 option =
        match foo with
        | Foo891.Foo foo -> Some foo
        | Foo891.Bar -> None
