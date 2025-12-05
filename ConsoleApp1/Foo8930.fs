namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8930 =
    | Foo of Foo8929
    | Bar

[<RequireQualifiedAccess>]
module Foo8930 =
    let foo: Foo8930 = Foo8930.Foo Foo8929.foo

    let tryGetFoo (foo: Foo8930) : Foo8929 option =
        match foo with
        | Foo8930.Foo foo -> Some foo
        | Foo8930.Bar -> None
