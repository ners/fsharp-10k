namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6250 =
    | Foo of Foo6249
    | Bar

[<RequireQualifiedAccess>]
module Foo6250 =
    let foo: Foo6250 = Foo6250.Foo Foo6249.foo

    let tryGetFoo (foo: Foo6250) : Foo6249 option =
        match foo with
        | Foo6250.Foo foo -> Some foo
        | Foo6250.Bar -> None
