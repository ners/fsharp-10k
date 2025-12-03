namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8866 = Foo of Foo8865 | Bar

[<RequireQualifiedAccess>]
module Foo8866 =
    let foo: Foo8866 = Foo8866.Foo Foo8865.foo
