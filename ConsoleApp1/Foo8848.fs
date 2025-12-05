namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8848 =
    | Foo of Foo8847
    | Bar

[<RequireQualifiedAccess>]
module Foo8848 =
    let foo: Foo8848 = Foo8848.Foo Foo8847.foo

    let tryGetFoo (foo: Foo8848) : Foo8847 option =
        match foo with
        | Foo8848.Foo foo -> Some foo
        | Foo8848.Bar -> None
