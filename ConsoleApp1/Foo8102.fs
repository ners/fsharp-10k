namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8102 = Foo of Foo8101 | Bar

[<RequireQualifiedAccess>]
module Foo8102 =
    let foo: Foo8102 = Foo8102.Foo Foo8101.foo
