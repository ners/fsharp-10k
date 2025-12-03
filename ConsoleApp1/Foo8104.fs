namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8104 = Foo of Foo8103 | Bar

[<RequireQualifiedAccess>]
module Foo8104 =
    let foo: Foo8104 = Foo8104.Foo Foo8103.foo
