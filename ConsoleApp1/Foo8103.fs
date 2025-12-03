namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8103 = Foo of Foo8102 | Bar

[<RequireQualifiedAccess>]
module Foo8103 =
    let foo: Foo8103 = Foo8103.Foo Foo8102.foo
