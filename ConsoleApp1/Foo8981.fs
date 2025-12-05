namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8981 =
    | Foo of Foo8980
    | Bar

[<RequireQualifiedAccess>]
module Foo8981 =
    let foo: Foo8981 = Foo8981.Foo Foo8980.foo

    let tryGetFoo (foo: Foo8981) : Foo8980 option =
        match foo with
        | Foo8981.Foo foo -> Some foo
        | Foo8981.Bar -> None
