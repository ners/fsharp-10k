namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8288 = Foo of Foo8287 | Bar

[<RequireQualifiedAccess>]
module Foo8288 =
    let foo: Foo8288 = Foo8288.Foo Foo8287.foo
