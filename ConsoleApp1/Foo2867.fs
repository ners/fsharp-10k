namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2867 = Foo of Foo2866 | Bar

[<RequireQualifiedAccess>]
module Foo2867 =
    let foo: Foo2867 = Foo2867.Foo Foo2866.foo
