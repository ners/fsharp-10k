namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8749 = Foo of Foo8748 | Bar

[<RequireQualifiedAccess>]
module Foo8749 =
    let foo: Foo8749 = Foo8749.Foo Foo8748.foo
