namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8867 = Foo of Foo8866 | Bar

[<RequireQualifiedAccess>]
module Foo8867 =
    let foo: Foo8867 = Foo8867.Foo Foo8866.foo
