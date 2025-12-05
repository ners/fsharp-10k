namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8239 =
    | Foo of Foo8238
    | Bar

[<RequireQualifiedAccess>]
module Foo8239 =
    let foo: Foo8239 = Foo8239.Foo Foo8238.foo

    let tryGetFoo (foo: Foo8239) : Foo8238 option =
        match foo with
        | Foo8239.Foo foo -> Some foo
        | Foo8239.Bar -> None
